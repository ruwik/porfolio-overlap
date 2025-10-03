
## Portfolio Overlap - GeekTrust

### Pre-requisites
- .NET Core SDK 3.1+

### How to run
- Windows: run `run.bat`
- macOS/Linux: run `bash run.sh`

Scripts perform:
- Build: `dotnet build -o geektrust`
- Run: `dotnet geektrust/geektrust.dll sample_input/input1.txt`

Program expects one argument: path to an input file containing commands.

### Commands
- CURRENT_PORTFOLIO FUND_1 FUND_2 ...
- CALCULATE_OVERLAP FUND_NEW
- OVERLAP_PERCENTAGE FUND_NEW (alias of CALCULATE_OVERLAP)
- ADD_STOCK FUND_NAME STOCK_NAME_WITH_SPACES

### Assumptions
- Funds are sourced from `data/mutual_funds.json`.
- Overlap = 2 × common / (size(A)+size(B)) × 100.
- Percentages rounded to 2 decimals.
- Print `FUND_NOT_FOUND` when a fund is unknown or arguments are invalid.

### Sample input (sample_input/input1.txt)
```
CURRENT_PORTFOLIO AXIS_BLUECHIP ICICI_PRU_BLUECHIP UTI_NIFTY_INDEX
CALCULATE_OVERLAP MIRAE_ASSET_EMERGING_BLUECHIP
CALCULATE_OVERLAP MIRAE_ASSET_LARGE_CAP
ADD_STOCK AXIS_BLUECHIP TCS
CALCULATE_OVERLAP MIRAE_ASSET_EMERGING_BLUECHIP
```

### Sample output
```
MIRAE_ASSET_EMERGING_BLUECHIP AXIS_BLUECHIP 39.13%
MIRAE_ASSET_EMERGING_BLUECHIP ICICI_PRU_BLUECHIP 38.10%
MIRAE_ASSET_EMERGING_BLUECHIP UTI_NIFTY_INDEX 65.52%
MIRAE_ASSET_LARGE_CAP AXIS_BLUECHIP 43.75%
MIRAE_ASSET_LARGE_CAP ICICI_PRU_BLUECHIP 44.62%
MIRAE_ASSET_LARGE_CAP UTI_NIFTY_INDEX 95.00%
MIRAE_ASSET_EMERGING_BLUECHIP AXIS_BLUECHIP 38.71%
MIRAE_ASSET_EMERGING_BLUECHIP ICICI_PRU_BLUECHIP 38.10%
MIRAE_ASSET_EMERGING_BLUECHIP UTI_NIFTY_INDEX 65.52%
```

### Multiple samples
- Edit `sample_input/input2.txt` and run: `dotnet geektrust/geektrust.dll sample_input/input2.txt`

### Tests and coverage
- Run tests: `dotnet test`
- With coverage: `dotnet test --collect="XPlat Code Coverage"`