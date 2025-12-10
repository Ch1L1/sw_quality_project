import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/contract/serializable.dart';

part 'fund_holding.g.dart';

@JsonSerializable(explicitToJson: true, includeIfNull: false)
class FundHolding extends Serializable {
  static const SHARES_KEY = 'shares';
  static const WEIGHT_KEY = 'weight';
  static const COMPANY_KEY = 'companyName';
  static const TICKER_KEY = 'ticker';

  @JsonKey(name: SHARES_KEY)
  final int shares;
  @JsonKey(name: WEIGHT_KEY)
  final double weight;

  @JsonKey(name: COMPANY_KEY)
  final String name;

  @JsonKey(name: TICKER_KEY)
  final String ticker;
  

  FundHolding({required this.shares, required this.weight, required this.name, required this.ticker});

  @override
  Map<String, dynamic> toJson() => _$FundHoldingToJson(this);

  factory FundHolding.fromJson(Map<String, dynamic> json) => _$FundHoldingFromJson(json);
}
