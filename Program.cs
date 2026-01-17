//*****************************************************************************
//** 3047. Find the Largest Area of Square Inside Two Rectangles    leetcode **
//*****************************************************************************
//** Computing unified bounds efficiently,                                   **
//** Understanding overlaps yields clarity,                                  **
//** Balancing edges reveals squares,                                        **
//** Extracting area returns answers.                                        **
//*****************************************************************************

long long largestSquareArea(int** bottomLeft, int bottomLeftSize, int* bottomLeftColSize, int** topRight, int topRightSize, int* topRightColSize) {
    long long maxArea = 0;

    for(int i = 0; i < bottomLeftSize; i++)
    {
        int blix = bottomLeft[i][0];
        int bliy = bottomLeft[i][1];
        int trix = topRight[i][0]; // Silly Rabbit, trix is for kids
        int triy = topRight[i][1];

        for(int j = 0; j < i; j++)
        {
            int l = blix > bottomLeft[j][0] ? blix : bottomLeft[j][0];
            int r = trix < topRight[j][0] ? trix : topRight[j][0];
            int b = bliy > bottomLeft[j][1] ? bliy : bottomLeft[j][1];
            int t = triy < topRight[j][1] ? triy : topRight[j][1];

            int x = r - l;
            int y = t - b;

            if(x > 0 && y > 0)
            {
                long long side = x < y ? x : y;
                long long area = side * side;
                maxArea = area > maxArea ? area : maxArea;
            }
        }
    }    
    return maxArea;
}