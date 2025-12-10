import 'package:flutter/material.dart';
import 'package:stock_hustler/common/extension/datetime_extension.dart';
import 'package:stock_hustler/common/extension/iterable_extension.dart';
import 'package:stock_hustler/common/widget/loading_future_builder.dart';
import 'package:stock_hustler/data/model/dataset.dart';
import 'package:stock_hustler/difference/widget/difference_table_page.dart';
import 'package:stock_hustler/ioc/ioc_container.dart';
import 'package:stock_hustler/select_datasets/service/dataset_service.dart';
import 'package:stock_hustler/template/page_template.dart';

const _SELECTION_LIMIT = 2;
const _DIVIDER = Divider(thickness: 1, height: 0);

class SelectDatasetsPage extends StatefulWidget {
  const SelectDatasetsPage({super.key});

  @override
  State<SelectDatasetsPage> createState() => _SelectDatasetsPageState();
}

class _SelectDatasetsPageState extends State<SelectDatasetsPage> {
  final _datasetService = get<DatasetService>();

  final _selectedDatasets = <Dataset>[];
  late final Future<List<Dataset>> _datasets;
  @override
  void initState() {
    _datasets = _datasetService.getAllDatasets();
    super.initState();
  }

  @override
  Widget build(BuildContext context) {
    final isAtSelectionLimit = _selectedDatasets.length == _SELECTION_LIMIT;

    return PageTemplate(
      title: 'Choose $_SELECTION_LIMIT of displayed datasets',
      bottomBarChild: _buildCompareButton(isAtSelectionLimit),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.center,
        spacing: 16.0,
        children: [
          Align(alignment: Alignment.center, child: _buildInfoText(context, isAtSelectionLimit)),
          LoadingFutureBuilder(
            future: _datasets,
            builder: (context, datasets) {
              return Expanded(
                child: SingleChildScrollView(
                  child: Column(
                    children: datasets
                        .map((x) => _buildFundHoldingCard(context, x, !isAtSelectionLimit))
                        .intersperseToList(_DIVIDER),
                  ),
                ),
              );
            },
          ),
        ],
      ),
    );
  }

  Widget _buildInfoText(BuildContext context, bool isAtSelectionLimit) {
    final numberOfSelectedDatasets = _selectedDatasets.length;
    final textTheme = Theme.of(context).textTheme;

    final selectionText = !isAtSelectionLimit
        ? _selectedDatasets.isEmpty
            ? 'Select by pressing on a dataset'
            : 'Select ${_SELECTION_LIMIT - numberOfSelectedDatasets} more dataset(s)'
        : 'Datasets selected. Proceed by pressing "Compare chosen datasets" button';

    return Column(
      spacing: 8.0,
      mainAxisAlignment: MainAxisAlignment.center,
      crossAxisAlignment: CrossAxisAlignment.center,
      children: [
        Text(selectionText),
        Text(
          'Unselect by pressing on selected dataset again',
          style: textTheme.labelLarge?.copyWith(color: textTheme.labelLarge!.color?.withAlpha(100)),
        ),
      ],
    );
  }

  Widget _buildFundHoldingCard(BuildContext context, Dataset dataset, bool enabled) {
    final theme = Theme.of(context);
    final colorScheme = theme.colorScheme;

    final isSelected = _selectedDatasets.contains(dataset);

    return ListTile(
      selectedTileColor: colorScheme.secondary,
      selectedColor: colorScheme.onSecondary,
      minVerticalPadding: 16.0,
      leading: isSelected ? Icon(Icons.check, color: colorScheme.onSecondary) : SizedBox(),
      selected: isSelected,
      enabled: isSelected || enabled,
      onTap: () => _onTileTap(dataset, isSelected),
      title: Text(dataset.dateTime.formattedDate),
    );
  }

  Widget _buildCompareButton(bool enabled) {
    return Align(
      alignment: Alignment.centerRight,
      child: FilledButton(
        onPressed: enabled ? _onComparePressed : null,
        child: Text('Compare selected datasets'),
      ),
    );
  }

  void _onComparePressed() {
    Navigator.of(context).push(
      MaterialPageRoute(builder: (context) => DifferenceTablePage(datasetsToCompare: _selectedDatasets)),
    );
  }

  void _onTileTap(Dataset dataset, bool isSelected) {
    setState(() => isSelected ? _selectedDatasets.remove(dataset) : _selectedDatasets.add(dataset));
  }
}
