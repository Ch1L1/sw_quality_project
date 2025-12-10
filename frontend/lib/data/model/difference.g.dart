// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'difference.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Difference _$DifferenceFromJson(Map<String, dynamic> json) => Difference(
      decreased: const NegatePercentageChangeConverter()
          .fromJson(json['reducedPositions'] as List),
      increased: (json['increasedPositions'] as List<dynamic>)
          .map((e) => FundHoldingChange.fromJson(e as Map<String, dynamic>))
          .toList(),
      added: (json['newPositions'] as List<dynamic>)
          .map((e) => FundHoldingChange.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$DifferenceToJson(Difference instance) =>
    <String, dynamic>{
      'reducedPositions':
          const NegatePercentageChangeConverter().toJson(instance.decreased),
      'increasedPositions': instance.increased.map((e) => e.toJson()).toList(),
      'newPositions': instance.added.map((e) => e.toJson()).toList(),
    };
