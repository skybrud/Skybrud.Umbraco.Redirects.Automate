@echo off

dotnet build src/Skybrud.Umbraco.Redirects.Automate --configuration Release /t:rebuild /t:pack -p:PackageOutputPath=../../releases/nuget