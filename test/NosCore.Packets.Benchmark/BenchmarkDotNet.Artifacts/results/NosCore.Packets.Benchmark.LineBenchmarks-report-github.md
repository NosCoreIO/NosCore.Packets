```

BenchmarkDotNet v0.15.8, Linux Ubuntu 24.04.5 LTS (Noble Numbat)
Intel Xeon Processor 2.10GHz, 1 CPU, 4 logical and 4 physical cores
.NET SDK 11.0.100-rc.3.26522.148
  [Host] : .NET 11.0.0 (11.0.0-rc.3.26522.148, 11.0.26.52348), X64 RyuJIT x86-64-v4

Toolchain=InProcessEmitToolchain  IterationCount=10  WarmupCount=3  

```
| Method   | Packet | Mean       | Error     | StdDev    | Gen0   | Allocated |
|--------- |------- |-----------:|----------:|----------:|-------:|----------:|
| **Validate** | **c_info** | **3,305.9 ns** | **370.95 ns** | **194.01 ns** | **0.0496** |   **6.93 KB** |
| **Validate** | **e_info** | **2,561.9 ns** | **175.82 ns** | **104.63 ns** | **0.0420** |   **5.99 KB** |
| **Validate** | **gmbr**   |   **919.6 ns** |  **69.85 ns** |  **36.53 ns** | **0.0153** |    **2.1 KB** |
| **Validate** | **guri**   | **1,260.7 ns** | **174.18 ns** | **115.21 ns** | **0.0191** |   **2.64 KB** |
| **Validate** | **in 1**   | **2,017.0 ns** | **510.79 ns** | **337.85 ns** | **0.0305** |   **4.07 KB** |
| **Validate** | **in 3**   | **1,951.7 ns** | **139.96 ns** |  **92.57 ns** | **0.0305** |   **4.07 KB** |
| **Validate** | **inv**    |   **932.7 ns** | **113.20 ns** |  **74.87 ns** | **0.0153** |    **2.1 KB** |
| **Validate** | **mv**     | **1,426.1 ns** | **317.65 ns** | **210.10 ns** | **0.0210** |    **2.9 KB** |
| **Validate** | **qslot**  |   **868.3 ns** |  **46.43 ns** |  **24.28 ns** | **0.0153** |    **2.1 KB** |
| **Validate** | **score**  | **1,975.2 ns** | **524.83 ns** | **347.15 ns** | **0.0305** |   **4.16 KB** |
| **Validate** | **st**     | **2,020.4 ns** | **139.14 ns** |  **72.77 ns** | **0.0343** |   **4.68 KB** |
| **Validate** | **su**     | **3,297.7 ns** | **889.52 ns** | **588.36 ns** | **0.0420** |   **5.99 KB** |
