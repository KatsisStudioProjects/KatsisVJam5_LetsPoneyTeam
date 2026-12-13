VAR firstMeet = true

{ firstMeet:
        -> Meet
    - else:
        -> NothingNew
}

=== Meet ===
Heya! You're new around here aren't you? #event meet
My name is Swift Shot, if you're looking for someone that know about fish, I'm your poney!
Just bring me a bait and I'll show you the ropes, okay?
-> END

=== NothingNew ===
Found any bait yet?
I have your fishing cane ready here so just need to get one!
-> END