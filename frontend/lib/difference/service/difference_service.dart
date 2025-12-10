import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:stock_hustler/data/model/difference.dart';

class DifferenceService {
  Future<Difference> getDifference({required String firstDatasetId, required String secondDatasetId}) async {
    final uri = Uri(
      scheme: 'http',
      host: 'stockhustler-bcfjaxhvcgfafcb2.polandcentral-01.azurewebsites.net',
      path: '/Dataset/compare/$firstDatasetId/$secondDatasetId',
    );
    final result = await http.get(uri);

    final jsonBody = jsonDecode(result.body) as Map<String, dynamic>;

    await Future.delayed(Duration(milliseconds: 200));

    return Difference.fromJson(jsonBody);
  }
}
