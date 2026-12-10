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

namespace TencentCloud.Cdn.V20180606.Models
{
    using System.Collections.Generic;

    public class ClsSearchLogs : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cursor for more search results
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }

        /// <summary>
        /// Whether all search results have been returned
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Listover")]
        public bool? Listover{ get; set; }

        /// <summary>
        /// Log content information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Results")]
        public ClsLogObject[] Results{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Context", this.Context);
            this.SetParamSimple(map, prefix + "Listover", this.Listover);
            this.SetParamArrayObj(map, prefix + "Results.", this.Results);
        }
    }
}

