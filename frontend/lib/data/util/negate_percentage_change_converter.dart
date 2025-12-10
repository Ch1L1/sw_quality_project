import 'package:json_annotation/json_annotation.dart';
import 'package:stock_hustler/data/model/fund_holding_change.dart';

class NegatePercentageChangeConverter implements JsonConverter<List<FundHoldingChange>, List<dynamic>> {
  const NegatePercentageChangeConverter();

  @override
  List<FundHoldingChange> fromJson(List<dynamic> json) {
    return json.map((item) {
      final json = Map<String, dynamic>.from(item as Map);
      json['percentageChange'] = -(json['percentageChange'] ?? 0);
      return FundHoldingChange.fromJson(json);
    }).toList();
  }

  @override
  List<dynamic> toJson(List<FundHoldingChange> fundHoldingChanges) =>
      fundHoldingChanges.map((e) => e.toJson()).toList();
}
