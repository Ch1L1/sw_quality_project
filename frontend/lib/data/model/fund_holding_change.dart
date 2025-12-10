import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/model/fund_holding.dart';

part 'fund_holding_change.g.dart';

@JsonSerializable(explicitToJson: true, includeIfNull: false)
class FundHoldingChange extends FundHolding {
  static const PERCENTAGE_CHANGE_KEY = 'percentageChange';

  @JsonKey(name: PERCENTAGE_CHANGE_KEY)
  final double? percentageChange;

  FundHoldingChange({
    required super.shares,
    required super.weight,
    this.percentageChange,
    required super.name,
    required super.ticker,
  });

  @override
  Map<String, dynamic> toJson() => _$FundHoldingChangeToJson(this);

  factory FundHoldingChange.fromJson(Map<String, dynamic> json) => _$FundHoldingChangeFromJson(json);

  FundHoldingChange copyWith({
    int? shares,
    double? weight,
    double? percentageChange,
    String? name,
    String? ticker,
  }) {
    return FundHoldingChange(
      shares: shares ?? this.shares,
      weight: weight ?? this.weight,
      percentageChange: percentageChange ?? this.percentageChange,
      name: name ?? this.name,
      ticker: ticker ?? this.ticker,
    );
  }
}
