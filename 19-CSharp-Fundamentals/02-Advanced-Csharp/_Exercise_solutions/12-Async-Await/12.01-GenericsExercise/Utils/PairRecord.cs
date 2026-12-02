namespace GenericsExercise.Utils;

// * Einzeiliger generischer Record: liefert Konstruktor, Properties, Wertgleichheit (==), ToString und Deconstruct automatisch.
public record PairRecord<T1, T2>(T1 First, T2 Second);
