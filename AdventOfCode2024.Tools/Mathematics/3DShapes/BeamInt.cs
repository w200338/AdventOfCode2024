namespace AdventOfCode2024.Tools.Mathematics._3DShapes;

using System.Diagnostics;
using Vectors;

[DebuggerDisplay("Pos: {Position}, Size: {Size}")]
public class BeamInt
{
	/// <summary>
	/// Position of beam
	/// </summary>
	public Vector3Int Position { get; set; }

	/// <summary>
	/// Size of beam
	/// </summary>
	public Vector3Int Size { get; set; }

	/// <summary>
	/// Create a beam
	/// </summary>
	/// <param name="position"></param>
	/// <param name="size"></param>
	public BeamInt(Vector3Int position, Vector3Int size)
	{
		Position = position;
		Size = size;
	}

	/// <summary>
	/// Check if point is in the beam
	/// </summary>
	/// <param name="point"></param>
	/// <returns></returns>
	public bool IsInBeam(Vector3Int point)
	{
		return point.X >= Position.X && 
		       point.X <= Position.X + Size.X && 
		       point.Y >= Position.Y && 
		       point.Y <= Position.Y + Size.Y && 
		       point.Z >= Position.Z &&
		       point.Z <= Position.Z + Size.Z;
	}

	public IEnumerable<Vector3Int> GetAllPositions()
	{
		if (Size == Vector3Int.Zero)
		{
			yield return Position;
			//return new List<Vector3Int> { Position };
		}
		else
		{
			//var positions = new List<Vector3Int>();

			for (int i = 0; i <= Size.X; i++)
			{
				for (int j = 0; j <= Size.Y; j++)
				{
					for (int k = 0; k <= Size.Z; k++)
					{
						yield return new Vector3Int(Position.X + i, Position.Y + j, Position.Z + k);
						//positions.Add();
					}
				}
			}

			//return positions;
		}
	}

	public BeamInt Clone()
	{
		return new BeamInt(new Vector3Int(Position), Size);
	}

	protected bool Equals(BeamInt other)
	{
		return Position.Equals(other.Position) && Size.Equals(other.Size);
	}

	/// <inheritdoc />
	public override bool Equals(object? obj)
	{
		if (ReferenceEquals(null, obj)) return false;
		if (ReferenceEquals(this, obj)) return true;
		if (obj.GetType() != this.GetType()) return false;
		return Equals((BeamInt) obj);
	}

	/// <inheritdoc />
	public override int GetHashCode()
	{
		return HashCode.Combine(Position, Size);
	}
}