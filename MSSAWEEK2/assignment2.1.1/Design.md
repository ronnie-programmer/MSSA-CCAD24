Vehicle (base class)
- Properties: Make, Model, Year
- Methods: Start(), Stop()

  Car : Vehicle
  - Properties: NumberOfDoors
  - Methods: OpenTrunk()

    SportsCar : Car
    - Properties: TopSpeed
    - Methods: ActivateLaunchControl()

  Truck : Vehicle
  - Properties: TowingCapacity
  - Methods: AttachTrailer()

Why: every vehicle shares Make/Model/Year and can Start/Stop,
so those live in Vehicle. Car and Truck inherit them and add
their own features. SportsCar is a Car with extra speed features.