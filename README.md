# CommandRunner
## Summary
The goal of this project is to provide an easy framework to launch jobs and check the status of simppoint generation. From PinPlay tools, this is unfortunately a five step process.
1. Generate whole program pinballs (wpb). This is unfortunately necessary to guarantee deterministic playback.
2. Generate bbprofiles off of the wpbs.
3. Use simpoint clustering to find regions, weights, and representative slices for each region.
4. Run the wpb and fast forward to each slice, record with an x3 warmup (100M slice, warm up of 300M).
5. You now have pinballs! Run them through the desired simulator of your choice, or turn them into ELFies.

## CommandRunner workflow
The workflow of this is the following order:
1. Identify the benchmarks and config's, and identify them in the provided SPEC root directory. Work off of the latest version (0000 vs. 0001, it will select 0001).
2. Find whole program pinballs (wpb). If they don't exist, do the following:
  a. Extract the run commands using "specinvoke -nn". Absolute path is used, we do not call source shrc.
  b. Generate run scripts for each benchmark instance (combination of benchmark and config that a run directory was found for).
  c. Submit these as slurm jobs with 64G of RAM (OOM occurred with 16G) and 4 day limits. Create directories within the provided output directory.
3. Find wpb bbprofiles. If they do not exist, do the following:
  a. Generate wpb bbprofile slurm script, and leave it in the directory with the wpb.
  b. Submit these as slurm jobs with the same parameters as above.
4. Find simpoints and weights. If they do not exist, do the following:
  a. Create slurm script to group simpoints, and put it in each benchmark instance directory with the bbprofile and wpb.
  b. Submit these as jobs.
5. Find simpoint pinballs. If they do not exist, do the following:
  a. Create a pinballs directory in each instance directory.
  b. Place a script in there to generate pinballs for each region defined in the simpoints.out and weights.out files, using the 'region-id' flag and a 3x warmup period as described above.
6. If simpoint pinballs exist, the program will exit. If you want more functionality, you may have to edit it and add them yourself.

# Run locally
## Prerequisites
1. Have SPEC. 
2. Have SDE. If you don't have it, you can download it here with:
```
wget https://downloadmirror.intel.com/913594/sde-external-10.7.0-2026-02-18-lin.tar.xz
tar -xvf sde-external-10.7.0-2026-02-18-lin.tar.xz
mv sde-external-10.7.0-2026-02-18-lin sde
rm sde-external-10.7.0-2026-02-18-lin.tar.xz
```
3. Have an output directory. This should be capable of receiving potentially several hundred GB, up to several TB.

## Configure to your environment
Change:
  in Program.cs:
    outputDir to your desired output path.
    specBaseDirectory to your spec base directory.
    sdePath to your path to SDE kit.

if no dotnet kit is available, check:
```
which dotnet
```

if nothing outputs, then load dotnet if on CS servers with:
```
module load dotnet-sdk/10.0.100
```
## Build and run
Retry  'which dotnet' and verify it outputs a path, and then run:
```
dotnet run
```

And that should be it! The goal for this was to be relatively simple.
