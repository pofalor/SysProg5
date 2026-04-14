namespace SysProgTemplate 
{
    public static class Samples
    {
        public static string StraightSample { get; set; } =
           @"PROG  START   0
    JMP   M2 
    JMP   M3
M1  WORD  40 
M2  BYTE  C""!""
M3  BYTE  12	
M4  SUB  R1 R2
    ADD  R3 R4
    CALL  M1
    INT   200	
    END 
            ";

        public static string RelativeSample { get; set; } =
   @"PROG  START   0
    JMP   [M2]
    JMP   [M3]
M1  WORD  40 
M2  BYTE  C""!""
M3  BYTE  12	
M4  SUB  R1 R2
    ADD  R3 R4
    CALL  [M1]
    INT   200	
    INT   [M4]
    END 
            ";

        public static string MixedSample { get; set; } =
   @"PROG  START   0
    JMP   M2 
    JMP   [M3]
M1  WORD  40 
M2  BYTE  C""!""
M3  BYTE  12	
M4  SUB  R1 R2
    ADD  R3 R4
    CALL  M1
    INT   200	
    INT   [M4]
    END 
            ";

    }
}
