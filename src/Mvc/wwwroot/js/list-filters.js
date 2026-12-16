(() => {
	"use strict";

	function normalizeText(value) {
		return value.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();
	}

	document.querySelectorAll("[data-list-filters]").forEach((form) => {
		const table = document.getElementById(form.getAttribute("aria-controls"));

		if (!table) {
			return;
		}

		const controls = Array.from(form.querySelectorAll("[data-filter-key]"));
		const status = form.querySelector("[data-filter-status]");
		const emptyMessage = table.querySelector("[data-filter-empty]");

		// Los valores se preparan una sola vez para evitar releer el DOM por cada búsqueda.

		const rows = Array.from(table.querySelectorAll("tbody [data-filter-row]")).map((row) => {
			const values = new Map();

			controls.forEach((control) => {
				const key = control.dataset.filterKey;
				values.set(key, row.getAttribute(`data-${key}`) ?? "");
			});

			return { element: row, values };
		});

		controls.filter((control) => control.tagName === "SELECT").forEach((control) => {
			if (control.options.length > 1) {
				return;
			}

			const values = new Set(rows.map((row) => row.values.get(control.dataset.filterKey)));

			Array.from(values).filter(Boolean).sort((first, second) =>
				first.localeCompare(second, "es")).forEach((value) => {
					control.add(new Option(value, value));
				});
		});

		rows.forEach((row) => {
			row.values.forEach((value, key) => row.values.set(key, normalizeText(value)));
		});

		function applyFilters() {
			const filters = controls.filter((control) => control.value.trim() !== "")
				.map((control) => ({
					key: control.dataset.filterKey,
					comparison: control.dataset.filterComparison,
					type: control.type,
					value: normalizeText(control.value),
				}));

			let visibleCount = 0;

			rows.forEach((row) => {
				const matches = filters.every((filter) => {
					const value = row.values.get(filter.key);

					if (filter.comparison === "contains") {
						return value.includes(filter.value);
					}

					if (filter.comparison === "exact") {
						return value === filter.value;
					}

					if (value === "") {
						return false;
					}

					const actual = filter.type === "number" ? Number(value) : value;
					const expected = filter.type === "number" ? Number(filter.value) : filter.value;

					if (filter.comparison === "min") {
						return actual >= expected;
					}

					return actual <= expected;
				});

				row.element.hidden = !matches;

				if (matches) {
					visibleCount++;
				}
			});

			if (emptyMessage) {
				emptyMessage.hidden = visibleCount !== 0;
			}

			status.textContent = `${visibleCount} de ${rows.length} registros`;
		}

		form.addEventListener("input", applyFilters);
		form.addEventListener("change", applyFilters);
		form.addEventListener("submit", (event) => event.preventDefault());

		form.addEventListener("reset", () => {
			// El evento reset precede al restablecimiento nativo de los controles.

			setTimeout(applyFilters, 0);
		});

		form.hidden = false;
		applyFilters();
	});
})();
