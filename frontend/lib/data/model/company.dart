import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/contract/serializable.dart';

part 'company.g.dart';

@JsonSerializable(explicitToJson: true, includeIfNull: false)
class Company extends Serializable {
  static const COMPANY_KEY = 'companyName';
  static const TICKER_KEY = 'ticker';

  @JsonKey(name: COMPANY_KEY)
  final String name;

  @JsonKey(name: TICKER_KEY)
  final String ticker;

  Company({required this.name, required this.ticker});

  @override
  Map<String, dynamic> toJson() => _$CompanyToJson(this);

  factory Company.fromJson(Map<String, dynamic> json) => _$CompanyFromJson(json);
}
