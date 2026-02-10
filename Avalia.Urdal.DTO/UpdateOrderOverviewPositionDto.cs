namespace Avalia.Urdal.DTO
{
    /// <summary>
    /// DTO for updating the position of an order overview item via drag and drop.
    /// </summary>
    public class UpdateOrderOverviewPositionDto
    {
        /// <summary>
        /// The ID of the item being dragged.
        /// </summary>
        public int DragItemId { get; set; }

        /// <summary>
        /// The ID of the target item where the dragged item is dropped.
        /// </summary>
        public int TargetItemId { get; set; }

        /// <summary>
        /// When true, insert the dragged item before the target item.
        /// When false, insert after the target item.
        /// </summary>
        public bool InsertBeforeTheTarget { get; set; }

        public bool InsertIntoTarget { get; set; }
    }
}
