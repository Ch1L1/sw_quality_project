extension IterableExtension<T> on Iterable<T> {
  Iterable<T> intersperse(T separator) sync* {
    final iterator = this.iterator;

    if (iterator.moveNext()) {
      yield iterator.current;
    }

    while (iterator.moveNext()) {
      yield separator;
      yield iterator.current;
    }
  }

  List<T> intersperseToList(T separator, {bool growable = true}) => intersperse(separator).toList(growable: growable);
}
