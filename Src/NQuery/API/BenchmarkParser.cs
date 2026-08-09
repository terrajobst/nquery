namespace NQuery
{
    // Public parse-only shim exposed solely so the original engine's parser can be
    // benchmarked in isolation against the baseline/refactored engines. The real Parser
    // type is internal; this is deliberately not part of the supported public API surface.
    public static class BenchmarkParser
    {
        public static object ParseQuery(string source)
        {
            NQuery.Compilation.Parser parser = new NQuery.Compilation.Parser(new ErrorCollector());
            return parser.ParseQuery(source);
        }
    }
}
