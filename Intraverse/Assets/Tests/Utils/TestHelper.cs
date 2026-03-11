/*
Copyright 2019 - 2024 Inetum

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

using System.Linq;
using umi3d.edk;

namespace Intraverse.Tests
{
    public static class TestHelper
    {
        /// <summary>
        /// Check if an operation type is contained within a transaction at least once.
        /// </summary>
        /// <typeparam name="OperationType"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static bool ContainsOperation<OperationType>(this Transaction t) where OperationType : Operation
        {
            return t.Any(x => x is OperationType);
        }

        /// <summary>
        /// Check if an operation type is contained within a transaction a certain number of times.
        /// </summary>
        /// <typeparam name="OperationType"></typeparam>
        /// <param name="t"></param>
        /// <param name="minNumberOfTimes">Default is one.</param>
        /// <param name="maxNumberOfTimes">Default is infinite.</param>
        /// <returns></returns>
        public static bool ContainsOperation<OperationType>(this Transaction t, int minNumberOfTimes = 1, int maxNumberOfTimes = int.MaxValue) where OperationType : Operation
        {
            int nbOfCorrespondingOperations = t.Where(x => x is OperationType)
                    .Cast<OperationType>()
                    .Count();

            return minNumberOfTimes <= nbOfCorrespondingOperations && nbOfCorrespondingOperations <= maxNumberOfTimes;
        }

        /// <summary>
        /// Check if an operation of some type and with some constraints is contained within a transaction at least once.
        /// </summary>
        /// <typeparam name="OperationType"></typeparam>
        /// <param name="t"></param>
        /// <param name="contentCheck">Supplementary conditions to satisfy for the operation.</param>
        /// <returns></returns>
        public static bool ContainsOperation<OperationType>(this Transaction t, System.Func<OperationType, bool> contentCheck) where OperationType : Operation
        {
            return t.Where(x => x is OperationType)
                    .Cast<OperationType>()
                    .Where(op => contentCheck(op))
                    .Any();
        }

        /// <summary>
        /// Check if an operation of some type and with some constraints is contained within a transaction a certain number of times.
        /// </summary>
        /// <typeparam name="OperationType"></typeparam>
        /// <param name="t"></param>
        /// <param name="contentCheck">Supplementary conditions to satisfy for the operation.</param>
        /// <param name="minNumberOfTimes">Default is one.</param>
        /// <param name="maxNumberOfTimes">Default is infinite</param>
        /// <returns></returns>
        public static bool ContainsOperation<OperationType>(this Transaction t, System.Func<OperationType, bool> contentCheck, int minNumberOfTimes = 1, int maxNumberOfTimes = int.MaxValue) where OperationType : Operation
        {
            int nbOfCorrespondingOperations = t.Where(x => x is OperationType)
                    .Cast<OperationType>()
                    .Where(op => contentCheck(op))
                    .Count();

            return minNumberOfTimes <= nbOfCorrespondingOperations && nbOfCorrespondingOperations <= maxNumberOfTimes;
        }
    }
}