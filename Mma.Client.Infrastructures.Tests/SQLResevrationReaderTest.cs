namespace Mma.Client.Infrastructures.Tests;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Utility;
using NSubstitute;
using NUnit.Framework;


[TestFixture]
public class SqlReservationReaderTests
{
    // --------------- helpers ----------------

    private static IDataReader BuildReader(IEnumerable<Dictionary<string, object?>> rows)
    {
        var list = rows.ToList();

        var reader = Substitute.For<IDataReader>();
        var idx = -1;

        // Columns map and ordinals
        var colOrder = new List<string>();
        if (list.Count > 0)
            colOrder = list[0].Keys.ToList();

        reader.Read().Returns(ci =>
        {
            idx++;
            return idx < list.Count;
        });

        reader.FieldCount.Returns(colOrder.Count);

        reader.GetName(Arg.Any<int>()).Returns(ci => colOrder[(int)ci[0]]);
        reader.GetOrdinal(Arg.Any<string>()).Returns(ci =>
        {
            var name = (string)ci[0];
            return colOrder.FindIndex(s => string.Equals(s, name, StringComparison.Ordinal));
        });

        reader.IsDBNull(Arg.Any<int>()).Returns(ci =>
        {
            int ord = (int)ci[0];
            var val = list[idx][colOrder[ord]];
            return val == null || val is DBNull;
        });

        reader.GetString(Arg.Any<int>()).Returns(ci =>
        {
            int ord = (int)ci[0];
            var val = list[idx][colOrder[ord]];
            return val switch
            {
                null or DBNull => throw new InvalidOperationException("Column is null"),
                string s => s,
                _ => val.ToString()!
            };
        });

        reader.GetDateTime(Arg.Any<int>()).Returns(ci =>
        {
            int ord = (int)ci[0];
            var val = list[idx][colOrder[ord]];
            return val switch
            {
                DateTime dt => dt,
                string s => DateTime.Parse(s),
                _ => throw new InvalidOperationException("Column is not DateTime")
            };
        });

        return reader;
    }

    private static (IDbConnection conn, IDbCommand cmd, IDataParameterCollection paramColl)
        BuildCommandWithParams(IDataReader readerToReturn, out List<IDbDataParameter> capturedParams)
    {
        capturedParams = new List<IDbDataParameter>();

        var conn = Substitute.For<IDbConnection>();
        var cmd  = Substitute.For<IDbCommand>();
        var paramCollection = Substitute.For<IDataParameterCollection>();

        // Parameters collection behaves like a simple list
        var list = capturedParams;
        paramCollection.Add(Arg.Any<object>()).Returns(ci =>
        {
            if (ci[0] is IDbDataParameter p)
            {
                list.Add(p);
            }

            return list.Count - 1;
        });
        var @params = capturedParams;
        paramCollection.GetEnumerator().Returns(ci => ((IEnumerable)@params).GetEnumerator());

        cmd.Parameters.Returns(paramCollection);

        // CreateParameter returns a fresh parameter each call
        cmd.CreateParameter().Returns(ci => Substitute.For<IDbDataParameter>());

        // ExecuteReader returns our fake data
        cmd.ExecuteReader().Returns(readerToReturn);

        // The connection returns this command
        conn.CreateCommand().Returns(cmd);

        return (conn, cmd, paramCollection);
    }

    // --------------- tests ----------------

    [Test]
    public void ReadCalendar_Returns_Events_In_Chronological_Order()
    {
        // rows for ReadCalendar query (no services in this query)
        var rows = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["EventID"]     = "E1",
                ["Description"] = "Event 1",
                ["DateDebut"]   = new DateTime(2025, 8, 20, 9, 0, 0),
                ["DateFin"]     = new DateTime(2025, 8, 20,10, 0, 0),
                ["MemberID"]    = "M1"
            },
            new()
            {
                ["EventID"]     = "E2",
                ["Description"] = "Event 2",
                ["DateDebut"]   = new DateTime(2025, 8, 20,10, 0, 0),
                ["DateFin"]     = new DateTime(2025, 8, 20,11,30, 0),
                ["MemberID"]    = "M1"
            }
        };
        var reader = BuildReader(rows);
        var (conn, cmd, _) = BuildCommandWithParams(reader, out var captured);

        var sut = new SqlReservationReader(conn);

        var cal = sut.ReadCalendar("LC1");

        var events = cal.GetEvents().ToList();
        Assert.That(events, Has.Count.EqualTo(2));

        Assert.That(events[0].Uid, Is.EqualTo("E1"));
        Assert.That(events[0].TimeSlot.Start, Is.EqualTo(new DateTime(2025,8,20,9,0,0)));
        Assert.That(events[0].TimeSlot.End,   Is.EqualTo(new DateTime(2025,8,20,10,0,0)));

        Assert.That(events[1].Uid, Is.EqualTo("E2"));
        Assert.That(events[1].TimeSlot.Start, Is.EqualTo(new DateTime(2025,8,20,10,0,0)));
        Assert.That(events[1].TimeSlot.End,   Is.EqualTo(new DateTime(2025,8,20,11,30,0)));

        // Parameter @room was added
        cmd.Received(1).CreateParameter();
        Assert.That(captured.Any(p => p.ParameterName == "@room" && Equals(p.Value, "LC1")), Is.True);
    }

    [Test]
    public void GetEventsForMember_GroupsServices_PerEvent_And_KeepsEmptyList()
    {
        // Rows for member M1:
        // E1 twice (S1, S2), then E2 once (no services -> ServiceID null)
        var rows = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["EventID"]     = "E1",
                ["Description"] = "Event 1",
                ["DateDebut"]   = new DateTime(2025, 8, 20,9, 0, 0),
                ["DateFin"]     = new DateTime(2025, 8, 20,10, 0, 0),
                ["MemberID"]    = "M1",
                ["ServiceID"]   = "S1",
                ["NomDeService"]= "Projecteur"
            },
            new()
            {
                ["EventID"]     = "E1",
                ["Description"] = "Event 1",
                ["DateDebut"]   = new DateTime(2025, 8, 20,9, 0, 0),
                ["DateFin"]     = new DateTime(2025, 8, 20,10, 0, 0),
                ["MemberID"]    = "M1",
                ["ServiceID"]   = "S2",
                ["NomDeService"]= "Materiel sonore"
            },
            new()
            {
                ["EventID"]     = "E2",
                ["Description"] = "Event 2",
                ["DateDebut"]   = new DateTime(2025, 8, 20,10, 0, 0),
                ["DateFin"]     = new DateTime(2025, 8, 20,11,30, 0),
                ["MemberID"]    = "M1",
                ["ServiceID"]   = null,
                ["NomDeService"]= null
            }
        };

        var reader = BuildReader(rows);
        var (conn, cmd, _) = BuildCommandWithParams(reader, out var captured);

        var sut = new SqlReservationReader(conn);

        var events = sut.GetEventsForMember("M1").ToList();

        // Should group to two events
        Assert.That(events, Has.Count.EqualTo(2));
        var e1 = events.Single(e => e.Uid == "E1");
        var e2 = events.Single(e => e.Uid == "E2");

        Assert.That(e1.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S1", "S2" }));
        Assert.That(e2.Services, Is.Not.Null);
        Assert.That(e2.Services, Is.Empty);

        // Parameter @matricule was added
        Assert.That(captured.Any(p => p.ParameterName == "@matricule" && Equals(p.Value, "M1")), Is.True);
        // No @room when room filter not supplied
        Assert.That(captured.Any(p => p.ParameterName == "@room"), Is.False);
    }

    [Test]
    public void GetEventsForMember_WithRoom_AddsRoomParameter()
    {
        var rows = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["EventID"]     = "E1",
                ["Description"] = "Event 1",
                ["DateDebut"]   = new DateTime(2025,8,20,9,0,0),
                ["DateFin"]     = new DateTime(2025,8,20,10,0,0),
                ["MemberID"]    = "M1",
                ["ServiceID"]   = "S1",
                ["NomDeService"]= "Projecteur"
            }
        };
        var reader = BuildReader(rows);
        var (conn, cmd, _) = BuildCommandWithParams(reader, out var captured);

        var sut = new SqlReservationReader(conn);

        var events = sut.GetEventsForMember("M1", "LC1");

        Assert.That(events, Has.Count.EqualTo(1));
        Assert.That(captured.Any(p => p.ParameterName == "@matricule" && Equals(p.Value, "M1")), Is.True);
        Assert.That(captured.Any(p => p.ParameterName == "@room" && Equals(p.Value, "LC1")), Is.True);
    }

    [Test]
    public void GetEventsForRoom_GroupsServices()
    {
        // Three rows: two for E10 (S1,S2) and one for E11 (null service)
        var rows = new List<Dictionary<string, object?>>
        {
            new()
            {
                ["EventID"]     = "E10",
                ["Description"] = "A",
                ["DateDebut"]   = new DateTime(2025, 9, 1, 9,  0, 0),
                ["DateFin"]     = new DateTime(2025, 9, 1, 10, 0, 0),
                ["MemberID"]    = "ZZ",
                ["ServiceID"]   = "S1",
                ["NomDeService"]= "Projecteur"
            },
            new()
            {
                ["EventID"]     = "E10",
                ["Description"] = "A",
                ["DateDebut"]   = new DateTime(2025, 9, 1, 9,  0, 0),
                ["DateFin"]     = new DateTime(2025, 9, 1, 10, 0, 0),
                ["MemberID"]    = "ZZ",
                ["ServiceID"]   = "S2",
                ["NomDeService"]= "Materiel sonore"
            },
            new()
            {
                ["EventID"]     = "E11",
                ["Description"] = "B",
                ["DateDebut"]   = new DateTime(2025, 9, 1, 11, 0, 0),
                ["DateFin"]     = new DateTime(2025, 9, 1, 12, 0, 0),
                ["MemberID"]    = "ZZ",
                ["ServiceID"]   = null,
                ["NomDeService"]= null
            }
        };

        var reader = BuildReader(rows);
        var (conn, cmd, _) = BuildCommandWithParams(reader, out var captured);

        var sut = new SqlReservationReader(conn);

        var events = sut.GetEventsForRoom("LC9");

        Assert.That(events, Has.Count.EqualTo(2));
        var e10 = events.Single(e => e.Uid == "E10");
        var e11 = events.Single(e => e.Uid == "E11");

        Assert.That(e10.Services.Select(s => s.ServiceId), Is.EquivalentTo(new[] { "S1", "S2" }));
        Assert.That(e11.Services, Is.Empty);

        // Parameter @roomId was added
        Assert.That(captured.Any(p => p.ParameterName == "@roomId" && Equals(p.Value, "LC9")), Is.True);
    }
}

