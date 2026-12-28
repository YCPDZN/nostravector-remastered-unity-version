#!/bin/bash
# Names used twice, anywhere in the game, also in the files that sim3 never compiles: only Unity would notice those. Prints nothing when all is well.
cd "$(dirname "$0")"
python3 - <<'P'
import re
s=open('sim3.csproj').read()
s=re.sub(r'\s*<Compile Include[^>]*/>','',s).replace('</Project>','<ItemGroup><Compile Include="../../Assets/Nostravector/**/*.cs"/></ItemGroup></Project>')
open('decls.csproj','w').write(s)
P
dotnet build decls.csproj -v q -o /tmp/decls 2>&1 | grep error | grep -vE "CS0246|CS0234|CS0400|CS0115|CS0103" | sed -E 's/\[.*//; s#.*/Nostravector/##' | sort -u
rm -f decls.csproj
