// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'dataset.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Dataset _$DatasetFromJson(Map<String, dynamic> json) => Dataset(
      id: json['id'] as String,
      dateTime: DateTime.parse(json['createdDate'] as String),
      fundHoldings: (json['holdings'] as List<dynamic>)
          .map((e) => FundHolding.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$DatasetToJson(Dataset instance) => <String, dynamic>{
      'id': instance.id,
      'createdDate': instance.dateTime.toIso8601String(),
      'holdings': instance.fundHoldings.map((e) => e.toJson()).toList(),
    };
