import 'package:flutter/material.dart';
import 'package:stock_hustler/data/model/fund_holding_change.dart';

class SortableDifferenceTable extends StatefulWidget {
  final List<FundHoldingChange> data;
  const SortableDifferenceTable({super.key, required this.data});

  @override
  State<SortableDifferenceTable> createState() => _SortableDifferenceTableState();
}

class _SortableDifferenceTableState extends State<SortableDifferenceTable> {
  int? _sortColumnIndex;
  bool _sortAscending = true;

  late List<FundHoldingChange> sortedData;

  @override
  void initState() {
    super.initState();
    sortedData = [...widget.data];
  }

  void _sort<T>(Comparable<T> Function(FundHoldingChange h) getField, int columnIndex, bool ascending) {
    sortedData.sort((a, b) {
      final aValue = getField(a);
      final bValue = getField(b);
      return ascending ? Comparable.compare(aValue, bValue) : Comparable.compare(bValue, aValue);
    });

    setState(() {
      _sortColumnIndex = columnIndex;
      _sortAscending = ascending;
    });
  }

  @override
  Widget build(BuildContext context) {
    final dataRows = sortedData.map((h) {
      return DataRow(
        cells: [
          DataCell(Text(h.name)),
          DataCell(Text(h.ticker)),
          DataCell(Text(h.shares.toString())),
          DataCell(Text('${h.weight.toStringAsFixed(2)}%')),
          DataCell(
            h.percentageChange == null
                ? Text('Added')
                : Row(
                    mainAxisAlignment: MainAxisAlignment.end,
                    children: [
                      Text('${h.percentageChange.toString()}%'),
                      h.percentageChange! >= 0
                          ? Icon(Icons.arrow_drop_up, color: Colors.green)
                          : Icon(Icons.arrow_drop_down, color: Colors.red),
                    ],
                  ),
            placeholder: h.percentageChange == null,
          ),
        ],
      );
    }).toList();

    return DataTable(
      sortColumnIndex: _sortColumnIndex,
      sortAscending: _sortAscending,
      columns: [
        DataColumn(
          label: Text('Company'),
          onSort: (i, asc) => _sort((h) => h.name, i, asc),
        ),
        DataColumn(
          label: Text('Ticker'),
          onSort: (i, asc) => _sort((h) => h.ticker, i, asc),
        ),
        DataColumn(
          label: Text('Shares'),
          numeric: true,
          onSort: (i, asc) => _sort((h) => h.shares, i, asc),
        ),
        DataColumn(
          label: Text('Weight'),
          numeric: true,
          onSort: (i, asc) => _sort((h) => h.weight, i, asc),
        ),
        DataColumn(label: Text('Change')),
      ],
      rows: dataRows,
    );
  }
}
