JJ.Build.Synthesizer
====================

This project is a trick to make JJ.AutoIncrementVersion generate the BuildNum.xml in the repo root of JJ.Synthesizer, not twice in two separate sub-folders. (Which also makes it insist there are two Directory.Build.props there.) Yes, JJ.AutoIncrementVersion should have looked upward in the folder hierarchy, but it doesn't right now.
