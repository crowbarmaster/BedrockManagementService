# Minecraft Bedrock management service

This project manages Minecraft Bedrock Dedicated Server and Minecraft Java Edition servers. Bedrock versions are tracked from the version manifest in `MMS_Files\bedrock_version_prop_manifest.json`, and Java versions from `MMS_Files\java_version_prop_manifest.json`.

For support, questions, or suggestions, please post an issue/discussion, or join my discord server: https://discord.gg/a8xVyNXxkX

## An application suite for running and controlling multiple Bedrock and Java dedicated servers

# Latest beta can be found here: https://github.com/crowbarmaster/BedrockManagementService/releases

## Project information

BedrockService started as a fork from Ravetroll's BedrockService, using TopShelf for multiple servers and a hidden server instance. This worked okay, but still required manual updates, lacked a way to add server instances while live, and using a WPF Console to merely monitor and send server commands was not enough for my wishes. It still would require you to interact with the server files directly, and if your server is remote, this can become a pain. My main goals for this project are as follows:

* A multiple server service run in the background. [Implemented]
* Add/remove/modify/monitor servers from the GUI remotely. [Implemented]
* Both Service and individual server persistence over failure (AKA WatchDog). [Implemented; needs further testing]
* Zero interaction with actual Minecraft server files and configs; all handled with service configuration. [Mostly implemented]
* Automatic server updates and deployment, all while leaving the configuration and added packs/worlds intact. [Implemented]
* Automatic backup system, with the ability to manage backups and rollback via GUI. [Implemented; needs further testing]
* Complete control of players, track known players, manage player permission and whitelist statuses and more. [Partially implemented, needs further testing]
* Pack manager to add/remove packs and worlds from servers via GUI. [Partially implemented, needs further testing]

TODO:
* Block more bad behavior in the GUI.
* Plans to add more information to the player manager.
* Pack manager still needs a way to determine installed MCWorld packs, most likely adding a service-specific configuration file to come.
* Implement a way to ignore updates to enable old version persistence, as well as possibly allowing initial deployment of various versions.
* Client needs debug information written to file.
* Bedrock server.properties keys are reconciled against the deployed version's manifest entry on each start (for example, white-list is renamed to allow-list). Java per-version property handling is not implemented yet.
* Testing of all systems. There is still plenty of bugs to work out still, GUI hangs and plenty of bad behavior is possible. Please feel free to open an issue on GitHub with info of the issue from the logs.

## Quick-start guide

!! NOTICE !!
You will need the .NET Desktop bundle runtimes, Located at the bottom of the following page: https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-9.0.0-windows-x64-installer

Java Edition servers run on JDK 25. The service downloads Oracle JDK 25 into its `Jdk25` folder automatically, so no system Java install is needed. Existing installs may still have an older `Jdk21` folder; it is not removed.

This service can be run strictly as a windows service, or as a regular console application.
Download the latest release and extract it to any directory. Run BedrockService.Service.exe. This downloads the latest copy of BDS (Bedrock Dedicated Server) from minecraft.net, deploys stock settings, and starts the server. You can then add or modify servers from the GUI Client.


### Install as a service

This service uses TopShelf to install, run and manage the service.

To install as a service, simply open a command prompt (or powershell) as Administrator, browse to the service directory, and run:
```
BedrockService.Service install
```
You should see a message stating the service installed successfully. By default, the service will install as "BedrockService" with automatic start. Many additional commandline arguments exist for TopShelf for custom control of the service installation, Please have a look at the documentation here: https://topshelf.readthedocs.io/en/latest/ for more information.

Once the service is installed, the recommended way to start, stop, or restart the service externally is to use the "net" command (Example: net start "BedrockService" in command prompt). Use the GUI Client to verify that the server(s) are running as intended.

## Service configuration files and directory layout

Default configurations are not shipped with the application. Please follow the quick-start guide to generate new config files. Once Generated, you will find that the paths Server and Service were created. 

* `MmsConfig` folder - service-managed state:
	* `ServerConfigs` - per-server configuration files, plus `PlayerRecords` (registered players) and `GlobalPlayers` (known players).
	* `BDSBuilds` (Bedrock) and `JavaBuilds` (Java) - downloaded server builds, including `BuildArchives` and `CoreFiles\Build_<version>`.
	* `LatestVer-<arch>.ini` and `VersionPropManifest-<arch>.json` - latest version and per-version property manifests.
* `Jdk25` folder - JDK used to run Java servers, downloaded automatically.
* `ServiceVersion.ini` - installed service version.
* Batch Folder - Contains a few batch files useful for installing/stating/stopping and removing the service from Windows Services. To use these please copy/move to BedrockService.Service.exe directory!
* BedrockService.Service.exe - core service executable.

Server settings are managed through the GUI client. `server.properties` is regenerated from the stored settings each time a Bedrock server starts, so change properties through MMS rather than editing that file directly. Registered and known player records are managed through the Player Manager in the GUI client.

## Client configuration and directory layout

As with the service, The Client will generate a config on first run. Simply start and close the application, no connection is necessary.

* Client\Configs folder - Contains one file, Config.conf. Only used to configure hosts to connect to.
* BedrockService.Client.exe - core client executable.

## Configuring hosts
Client Config.conf:

```
[Hosts]
host1=127.0.0.1:19134
```

This file has one section defined by [Hosts]. Entry format: HostName=IPAddress:Port. You can change the name and address to whatever/wherever you wish. You Can also add more than one host for easy multiple host management.

The GUI Still has plenty of forms work to do, it’s a bit lower on the list. Constant progress will continue. With most everything I had initially hoped for currently working, I will be spending plenty of time weeding out bugs. Please feel free to drop me a message or post if you have any concerns or suggestions to offer on the MinecraftForum page located here:
https://www.minecraftforum.net/forums/minecraft/discussion/3120644-windows-bedrock-multi-host-multi-server-dedicated

## Testing

Run the unit tests from the repository root:

```
dotnet test MinecraftService\ServiceTests\MMS_Tests.csproj --filter "Category!=Integration"
```

Tests tagged `Integration` start the real service. They need internet access to Mojang and can end the test host when startup fails, so run them only when you intend to: `--filter "Category=Integration"`.

Some file-based fixture tests use paths relative to the test working directory and can fail if it differs.

## Release

* Closing a pull request triggers the `BMSBuild.yml` workflow, which builds a prerelease.
* `BMSBuildStable.yml` is run manually (`workflow_dispatch`) to build a stable release.
* `CheckJavaVersion.yml` checks Java versions every 4 hours.

