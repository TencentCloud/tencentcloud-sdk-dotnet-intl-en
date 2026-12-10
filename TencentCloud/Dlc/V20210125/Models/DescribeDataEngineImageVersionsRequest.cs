/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DescribeDataEngineImageVersionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Types of engines: SQL, SparkBatch, StandardSpark, and StandardPresto
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineType")]
        public string EngineType{ get; set; }

        /// <summary>
        /// Sort field: InsertTime (Insertion time, default), UpdateTime (Update time)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// Sort order: false (descending, default), true (ascending)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Asc")]
        public bool? Asc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EngineType", this.EngineType);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "Asc", this.Asc);
        }
    }
}

