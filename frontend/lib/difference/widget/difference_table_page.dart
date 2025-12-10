import 'package:flutter/material.dart';
import 'package:stock_hustler/common/widget/loading_future_builder.dart';
import 'package:stock_hustler/data/model/dataset.dart';
import 'package:stock_hustler/data/model/difference.dart';
import 'package:stock_hustler/difference/service/difference_service.dart';
import 'package:stock_hustler/difference/widget/sortable_difference_table.dart';
import 'package:stock_hustler/ioc/ioc_container.dart';
import 'package:stock_hustler/template/page_template.dart';

class DifferenceTablePage extends StatefulWidget {
  final List<Dataset> datasetsToCompare;
  const DifferenceTablePage({super.key, required this.datasetsToCompare});

  @override
  State<DifferenceTablePage> createState() => _DifferenceTablePageState();
}

class _DifferenceTablePageState extends State<DifferenceTablePage> {
  final _differenceService = get<DifferenceService>();
  late final Future<Difference> _difference;

  @override
  void initState() {
    _difference = _differenceService.getDifference(
      firstDatasetId: widget.datasetsToCompare[0].id,
      secondDatasetId: widget.datasetsToCompare[1].id,
    );

    super.initState();
  }

  @override
  Widget build(BuildContext context) {
    return PageTemplate(
      title: 'Difference Table',
      child: SingleChildScrollView(
        child: Center(
          child: LoadingFutureBuilder(
            future: _difference,
            builder: (context, difference) {
              if (difference.isEmpty) {
                return Text('There is no difference between chosen datasets');
              }

              return SortableDifferenceTable(data: difference.allHoldings);
            },
          ),
        ),
      ),
    );
  }
}
