import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/contract/serializable.dart';
import 'package:stock_hustler/data/model/fund_holding_change.dart';
import 'package:stock_hustler/data/util/negate_percentage_change_converter.dart';

part 'difference.g.dart';

@JsonSerializable(explicitToJson: true, includeIfNull: false)
class Difference extends Serializable {
  static const DECREASED_KEY = 'reducedPositions';
  static const INCREASED_KEY = 'increasedPositions';
  static const ADDED_KEY = 'newPositions';

  @JsonKey(name: DECREASED_KEY)
  @NegatePercentageChangeConverter()
  final List<FundHoldingChange> decreased;
  @JsonKey(name: INCREASED_KEY)
  final List<FundHoldingChange> increased;
  @JsonKey(name: ADDED_KEY)
  final List<FundHoldingChange> added;

  Difference({required this.decreased, required this.increased, required this.added});

  @override
  Map<String, dynamic> toJson() => _$DifferenceToJson(this);

  factory Difference.fromJson(Map<String, dynamic> json) => _$DifferenceFromJson(json);
}

extension DifferenceExtension on Difference {
  bool get isEmpty => increased.isEmpty && decreased.isEmpty && added.isEmpty;

  List<FundHoldingChange> get allHoldings {
    return decreased
      ..addAll(increased)
      ..addAll(added);
  }
}
