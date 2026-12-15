# Design System

## Direction

An institutional operations desk: off-white paper-like surfaces, precise red status marks, dense but breathable typography, and a persistent navigation rail. The design inherits the university's red circular BU identity while behaving like a serious quality-management workspace.

## Tokens

- `--ink`: near-black navy for text and navigation
- `--brand`: university red for active and urgent states
- `--paper`: warm page background
- `--surface`: white working surface
- `--line`: cool gray dividers
- `--success`, `--warning`, `--danger`: semantic status colors
- 12px and 14px radii; pills reserved for status and compact filters

## Typography

Use Inter or the platform sans-serif stack for the entire operating interface. Keep labels compact and uppercase only where they behave as table metadata.

## Interaction

React state swaps module content without a page reload. Forms use inline progressive disclosure. Mobile navigation collapses behind one explicit menu control.

## Components

- Brand lockup and sidebar navigation
- Context header with search and notification controls
- Status strip with operational totals
- ENG.6 implementation status summary
- Unit management table and inline create form
- Loading, empty, success and API error states

## Responsive Rules

At tablet widths the right activity column stacks below the primary content. Below 760px the navigation becomes an overlay, tables allow horizontal scrolling, and summary metrics form a two-column grid.
