import 'package:stock_hustler/data/contract/identifiable.dart';
import 'package:stock_hustler/data/contract/serializable.dart';

abstract interface class IdentifiableSerializable implements Identifiable, Serializable {}

abstract class IdentifiableSerializableBase extends IdentifiableBase implements IdentifiableSerializable {
  const IdentifiableSerializableBase({required super.id});
}
