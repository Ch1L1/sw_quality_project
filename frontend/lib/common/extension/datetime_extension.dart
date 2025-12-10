import 'package:intl/intl.dart';

extension DatetimeExtension on DateTime {
  String get formattedDate => DateFormat('dd. MMM yyyy').format(this);
}
