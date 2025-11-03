# Mma.Client

## Auteurs

- **Katchynky Roman**

## Description

`Mma.Client` est une application graphique pour consulter les occupations d'une salle de réunion. Elle permet, entre autres choses, de connaître l'occupation actuelle de la salle et de consulter les occupations par jour. Avec la possibilités au utilisateurs verifiées de reserver la salle entre 8h et 17h30.

L'application est à déployer sur des écrans tactiles installés devant les accès à la salle de réunion.

![Mma.Client](/images/EcranDeStart.png)

## File System

```
|--mma-client
    |--Mma.Client.App
        |--resources
            |--users.csv  
            |--rooms.csv
            |--Calendar.ics  
    |--Mma.Client.Domains
    |--Mma.Client.Infrastructures
    |--Mma.Client.Presentations
    |--Mma.Client.Views
```


## Construction

```bash
# Clonez le dépôt
> git clone https://git.helmo.be/lessons/info/ue36/activiteintegrative/mma.client.git

> cd [le chemin vers le dépôt local] # Accédez au répertoire du projet
> dotnet restore # Installez les dépendances 
> dotnet build # Construisez le projet
> dotnet test # Exécutez les tests unitaires
```

## Prérequis

Vous devez avoir le SDK .NET 8 installé sur votre machine. Pour récupérer le projet, il est préférable d'avoir un client `git` installé. Enfin, nous vous recommandons d'utiliser un EDI comme Rider ou Visual Studio 2022.

Il faut lancer a l'interieure du projet Mma.Client.App.

Il faut etre connecte au vpn de l'ecole.

### **Arguments pour run le projet**

- `-room,    -r (required)` : nom de la salle à consulter
- `-args,    -a (optional)` : chemin vers le répertoire contenant les fichiers CSV et ICS
- `-database -d (optional)` : chaîne de connexion à la base de données
- `-user -u (optional)`  : nom de l'utilisateur
- `-password -p (optional)` : mot de passe de l'utilisateur

# **Guide pour run via fichier**

### ligne de commande pour run le projet
> dotnet run -- -room [nom de la salle] -args [chemin vers le répertoire contenant les fichiers CSV et ICS] 

### Exemple :
>

## <u> Prerequis :</u>

### Files :
- users.csv
- rooms.csv
- Calendar.ics

### Example :
```
|--src relative to the project or absolute path
    |--resources
        |--users.csv  
        |--rooms.csv
        |--Calendar.ics  
```



# **Guide pour run via base de donnée**

### <u>**ATTENTION** </u>:

Il faut lancer la commande a l'interieure du projet Mma.Client.App et etre connecte au vpn de l'ecole.

Il est interessant de lancer la commande d'example pour avoir plus de données dans la base de donnée.

## <u> Prerequis :</u>

#### - Connection valide a la base de donnée.
#### - Connection au vpn de l'école, si vous n'êtes pas sur le réseau de l'école.

#### <u>Exemple de connection : </u>
- IP : 192.168.132.200
- Username : E200040
- Password : 0040


### <u>ligne de commande pour run le projet </u>:
>dotnet run --project [Nom de projet .csproj] -- -r [nom de la salle] -d [IP bd] -u [nom de l'utilisateur] -p [mot de passe de l'utilisateur]

#### <u> Example </u>:
>dotnet run --project Mma.Client.App.csproj -- -r "LC1" -d "192.168.132.200" -u "E200040" -p "0040"

## Example d'utilisation :

### Faire une reservation :

![Mma.Client.reservation](/images/EcranAjout.png)

Pour poursuivre a la reservation il faut cliquer sur le bouton "reserver" et remplir les champs necessaires.

Les services sont optionnels.

### Consulter un jour :

![Mma.Client.consulter](/images/EcranConsulter.png)

Pour consulter les reservations d'un jour il faut cliquer sur le bouton "->" et choisir une date valide.