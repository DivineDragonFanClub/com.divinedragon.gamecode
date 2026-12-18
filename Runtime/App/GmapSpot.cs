using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class GmapSpot
	{
		public enum State
		{
			ReserveHide,
			Hide,
			ReserveActive,
			Active,
			ReserveCannotEnter,
			CannotEnter,
			ReserveBroken,
			Broken,
			CanSearch
		}

		public enum EncountType
		{
			None,
			Exturmination,
			TrainingFilene,
			TrainingBrodia,
			TrainingSolum,
			TrainingIrcion
		}
	}
}
