// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'fund_holding_change.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

FundHoldingChange _$FundHoldingChangeFromJson(Map<String, dynamic> json) =>
    FundHoldingChange(
      shares: (json['shares'] as num).toInt(),
      weight: (json['weight'] as num).toDouble(),
      percentageChange: (json['percentageChange'] as num?)?.toDouble(),
      name: json['companyName'] as String,
      ticker: json['ticker'] as String,
    );

Map<String, dynamic> _$FundHoldingChangeToJson(FundHoldingChange instance) =>
    <String, dynamic>{
      'shares': instance.shares,
      'weight': instance.weight,
      'companyName': instance.name,
      'ticker': instance.ticker,
      if (instance.percentageChange case final value?)
        'percentageChange': value,
    };
