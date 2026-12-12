namespace OfficeC2ROfflineInstaller;

internal static class LegacyOfficeMsi {
    // MsiEnumProducts returns canonical 38-character GUIDs. Only accept suite
    // and application SKUs, not language packs, viewers or shared components.
    public static int? GetBitness(string code) {
        if (code.Length != 38 || code[1] is not ('9' or 'A' or 'B' or 'C')) {
            return null;
        }

        // Office 2003 (KB832672): {WXssLLLL-6000-11D3-8CFE-0150048383C9}.
        if (code.EndsWith("-6000-11D3-8CFE-0150048383C9}", StringComparison.Ordinal)) {
            return code.Substring(3, 2) switch {
                "11" or "12" or "13" or "15" or "16" or "17" or "18" or "19" or "1A" or "1B"
                    or "3A" or "3B" or "44" or "51" or "53" or "A1" or "CA" or "E0" or "E3" or "FD" => 32,
                _ => null
            };
        }

        // Office 2007/2010 (KB928516, KB2186281): {BRMM0000-ssss-0000-p000-0000000FF1CE}.
        if (!code.EndsWith("-0000000FF1CE}", StringComparison.Ordinal)) {
            return null;
        }

        var parts = code.Split('-');

        if (parts.Length != 5 || parts[0].Length != 9 || parts[2] != "0000" ||
            parts[1] is not ("0011" or "0012" or "0013" or "0014" or "0015" or "0016" or "0017" or "0018" or "0019"
                or "001A" or "001B" or "0029" or "002B" or "002E" or "002F" or "0030" or "0031" or "0033" or "0035" or "0037"
                or "003A" or "003B" or "0044" or "0051" or "0053" or "0057" or "00A1" or "00A3" or "00BA" or "00CA" or "00E0")) {
            return null;
        }

        return parts[0].Substring(3) switch {
            "120000" or "140000" when parts[3] == "0000" => 32,
            "140000" when parts[3] == "1000" => 64,
            _ => null
        };
    }
}
