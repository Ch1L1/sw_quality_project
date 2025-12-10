import 'package:flutter/material.dart';
import 'package:stock_hustler/common/util/reference_wrapper.dart';

class LoadingFutureBuilder<T> extends StatelessWidget {
  final Future<T> future;
  final Widget Function(BuildContext, T) builder;
  final T? initialData;
  final Widget? waitingForDataWidget;

  const LoadingFutureBuilder({
    super.key,
    required this.future,
    required this.builder,
    this.initialData,
    this.waitingForDataWidget,
  });

  @override
  Widget build(BuildContext context) {
    // ignore: prefer_const_declarations
    final isTNullable = null is T;
    if (isTNullable) {
      return _buildHandlingNullUnsafeFuture<ReferenceWrapper<T?>>(
        future: future.then(ReferenceWrapper.new),
        builder: (context, lastWrappedValue) => builder(context, lastWrappedValue.wrapped as T),
        initialData: ReferenceWrapper(initialData),
        waitingForDataWidget: waitingForDataWidget,
      );
    }

    return _buildHandlingNullUnsafeFuture(
      future: future,
      builder: builder,
      initialData: initialData,
      waitingForDataWidget: waitingForDataWidget,
    );
  }
}

Widget _buildHandlingNullUnsafeFuture<T>({
  required Future<T>? future,
  T? initialData,
  required Widget Function(BuildContext, T) builder,
  Widget? waitingForDataWidget,
}) {
  return FutureBuilder<T>(
    future: future,
    initialData: initialData,
    builder: (context, snapshot) => buildHandledAsyncSnapshotNullUnsafe(
      context: context,
      builder: builder,
      snapshot: snapshot,
      waitingForDataWidget: waitingForDataWidget,
    ),
  );
}

Widget buildHandledAsyncSnapshotNullUnsafe<T>({
  required BuildContext context,
  required AsyncSnapshot<T> snapshot,
  T? initialData,
  Widget? waitingForDataWidget,
  required Widget Function(BuildContext, T) builder,
  Widget Function(BuildContext, Object)? errorBuilder,
}) {
  if (snapshot.hasError) {
    final error = snapshot.error ?? StateError('snapshot.hasError was true but snapshot.error is null');
    if (errorBuilder != null) {
      return errorBuilder(context, error);
    }
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: SelectableText('The following error occurred:\n${snapshot.error}'),
      ),
    );
  }

  if (!snapshot.hasData) {
    return waitingForDataWidget ?? const Center(child: CircularProgressIndicator());
  }
  // ignore: null_check_on_nullable_type_parameter
  return builder(context, snapshot.data!);
}
