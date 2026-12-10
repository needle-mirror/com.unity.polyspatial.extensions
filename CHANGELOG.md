---
uid: ps-changelog
---
# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [4.0.1] - 2026-12-10

### Fixed
- Restricted the `PolySpatialStereoFramebufferCamera_Shaders` runtime test to the Editor. Standalone players only include shaders that something in the build references, so `Shader.Find` returned null for the stereo framebuffer shader graphs in player test runs.

## [4.0.0] - 2026-12-09

### Changed
- Release of 4.0.0.

## [4.0.0-exp.1] - 2026-12-02

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security

## [3.3.2] - 2026-10-08

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security

## [3.3.1] - 2026-09-24

Version incremented to synchronize with other PolySpatial and visionOS package versions.

## [3.2.2] - 2026-07-30

## [3.2.1] - 2026-07-22

Version incremented to synchronize with other PolySpatial and visionOS package versions.

## [3.2.0] - 2026-07-15

Version incremented to synchronize with other PolySpatial and visionOS package versions.

## [3.1.0] - 2026-02-20

## [3.0.5] - 2026-01-08

## [3.0.3-pre.4] - 2025-11-19

## [3.0.3-pre.1] - 2025-10-13

## [3.0.2] - 2025-10-06

## [3.0.1] - 2025-10-03

## [3.0.0] - 2025-09-30

## [2.4.3] - 2025-09-29

## [2.4.2] - 2025-09-23

## [2.3.1] - 2025-05-12

## [2.2.4] - 2025-03-05

### Fixed
- Fix compile errors on tvOS.

## [2.1.2] - 2024-11-26

### Added

### Changed
- Android no longer excluded from asmdef's.

### Deprecated

### Removed

### Fixed
- Fixed ArgumentNullException that is sometimes thrown by PolySpatialStereoFramebufferRenderer.OnValidate.

### Security

## [2.0.4] - 2024-09-25

### Added

### Changed
- Exclude Android from runtime asmdef's.
- Update minimum Editor version to 6000.0.22f1.

### Deprecated

### Removed

### Fixed

### Security

## [2.0.0-pre.11] - 2024-08-12

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security

## [2.0.0-pre.9] - 2024-07-24

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security
