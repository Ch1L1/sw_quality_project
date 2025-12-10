import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/contract/identifiable_serializable.dart';
import 'package:stock_hustler/data/model/fund_holding.dart';

part 'dataset.g.dart';

@JsonSerializable(explicitToJson: true, includeIfNull: false)
class Dataset extends IdentifiableSerializableBase {
  @JsonKey(name: 'createdDate')
  final DateTime dateTime;

  @JsonKey(name: 'holdings')
  final List<FundHolding> fundHoldings;

  Dataset({required super.id, required this.dateTime, required this.fundHoldings});

  @override
  Map<String, dynamic> toJson() => _$DatasetToJson(this);

  factory Dataset.fromJson(Map<String, dynamic> json) => _$DatasetFromJson(json);
}
