VAR poney_id = -1
VAR isIntro = true

{ isIntro:
        -> Intro
    - else:
        -> NothingNew
}

== Intro ==
This is the game intro
-> END

== NothingNew ==
Sentence before player go back to village
-> END