import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:stock_hustler/data/model/dataset.dart';

class DatasetService {
  Future<List<Dataset>> getAllDatasets() async {
    final uri = Uri(
      scheme: 'https',
      host: 'stockhustler-bcfjaxhvcgfafcb2.polandcentral-01.azurewebsites.net',
      path: '/Dataset/list',
    );
    final result = await http.get(uri);

    final jsonBody = jsonDecode(result.body) as List<dynamic>;

    await Future.delayed(Duration(milliseconds: 200));

    return jsonBody.map((json) => Dataset.fromJson(json)).toList();
  }
}
