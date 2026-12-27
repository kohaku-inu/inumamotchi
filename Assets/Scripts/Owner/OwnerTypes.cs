// what the owner is doing right now
public enum OwnerState { Asleep, Stirring, SittingUp, Moving, Eating, Idle }

// what someone asks the owner to do
public enum OwnerRequest { WakeUp, SitUp, GoEat }

// who asked: the dog (through a task) or the owner itself (its own timer)
public enum RequestSource { Dog, Self }