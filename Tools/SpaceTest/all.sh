run(){ g=$1; shift; n="$g-$(echo $*|tr ' ' '_')"; (GUILD=$g timeout 420 dotnet /home/claude/binm/sim3.dll $* > /tmp/s/$n.txt 2>&1; echo "exit $?" >> /tmp/s/$n.txt); }
export -f run
mkdir -p /tmp/s; rm -f /tmp/s/*
printf '%s\n' "3 cygnus storm" "3 cygnus bridge" "3 cygnus kill" "3 cygnus ship" "0 cygnus storm" "0 cygnus bridge" "3 mountain" "3 decks 1" "0 decks 2" "0 decks 3" "0 play" "0 keys" "0 homes" "0 guild" "0 hints" "0 storms" "0 climate" "0 lodge" "0 new" "3 far" "0 diplomacy" "0 folk" "0 carax" "0 test" "3 james chain" "3 james hak" "3 james coup" "3 james earth" "0 sit" "3 james fight .6 4" "0 mascar" "0 menus" | xargs -P 2 -I{} bash -c 'run {}'
