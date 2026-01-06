# Train Station Analyzer

A C# console application that finds stations where all trains stop.

## Description

This program analyzes train schedules to identify which stations are common stops for all trains. Given a matrix of train-station data, it determines which stations every train visits.

## How It Works

1. Enter the number of trains and stations
2. For each train, enter which stations it stops at (1 = stops, 0 = skips)
3. The program outputs which stations all trains have in common

## Input

- First line: Number of trains `T` and stations `S` (space-separated)
- Next T lines: Stop pattern for each train (S values of 0 or 1)

## Output

An array indicating each station: 1 if all trains stop there, 0 otherwise.

## Usage

```bash
dotnet run
```

## Example

```
3 4
1 1 0 1
1 0 1 1
1 1 1 1
1 0 0 1
```

(Stations 1 and 4 are common stops for all trains)

## Files

- `Program.cs` - Main application source code
