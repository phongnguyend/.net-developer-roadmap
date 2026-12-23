#!/usr/bin/env dotnet
#:include Parcel.cs

var parcel = new Parcel(42, Environment.GetEnvironmentVariable("DOCK") ?? "A");
Console.WriteLine(parcel.Label);
