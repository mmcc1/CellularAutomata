namespace CellularAutomata
{
    public class Conway
    {
        #region Conway's Game of Life Rules

        public List<Neighbour> UpdateGeneration(List<Neighbour> neighbours)
        {
            for (int i = 0; i < neighbours.Count; i++)
            {
                Neighbour cell = neighbours[i];

                int liveNeighbours = cell.Neighbours.Count;

                cell.isAlive = liveNeighbours == 3 ||
                               (cell.isAlive && liveNeighbours == 2);
            }

            return neighbours;
        }

        #endregion
    }
}
