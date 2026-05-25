@echo off
dotnet build src/Skybrud.Umbraco.Redirects.Automate --configuration Debug /t:rebuild /t:pack -p:PackageOutputPath=c:\nuget\Umbraco17