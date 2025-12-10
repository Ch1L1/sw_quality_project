// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'fund_holding.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

FundHolding _$FundHoldingFromJson(Map<String, dynamic> json) => FundHolding(
      shares: (json['shares'] as num).toInt(),
      weight: (json['weight'] as num).toDouble(),
      name: json['companyName'] as String,
      ticker: json['ticker'] as String,
    );

Map<String, dynamic> _$FundHoldingToJson(FundHolding instance) =>
    <String, dynamic>{
      'shares': instance.shares,
      'weight': instance.weight,
      'companyName': instance.name,
      'ticker': instance.ticker,
    };
