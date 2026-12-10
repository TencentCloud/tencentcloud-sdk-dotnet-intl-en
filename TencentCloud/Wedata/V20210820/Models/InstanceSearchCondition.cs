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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class InstanceSearchCondition : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task Scheduling Cycle Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleList")]
        public string[] CycleList{ get; set; }

        /// <summary>
        /// Start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateFrom")]
        public string DateFrom{ get; set; }

        /// <summary>
        /// Expire Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateTo")]
        public string DateTo{ get; set; }

        /// <summary>
        /// Instance Filtering Conditions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Instance")]
        public InstanceCondition Instance{ get; set; }

        /// <summary>
        /// Fuzzy Query Keywords
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keyword")]
        public string Keyword{ get; set; }

        /// <summary>
        /// Sorting Method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// Sort Fields
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortCol")]
        public string SortCol{ get; set; }

        /// <summary>
        /// Instance Status Type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StateList")]
        public string[] StateList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "CycleList.", this.CycleList);
            this.SetParamSimple(map, prefix + "DateFrom", this.DateFrom);
            this.SetParamSimple(map, prefix + "DateTo", this.DateTo);
            this.SetParamObj(map, prefix + "Instance.", this.Instance);
            this.SetParamSimple(map, prefix + "Keyword", this.Keyword);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "SortCol", this.SortCol);
            this.SetParamArraySimple(map, prefix + "StateList.", this.StateList);
        }
    }
}

