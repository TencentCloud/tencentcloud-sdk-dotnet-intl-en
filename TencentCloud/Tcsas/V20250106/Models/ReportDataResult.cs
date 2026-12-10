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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class ReportDataResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Base64-encoded result data.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataResult")]
        public string DataResult{ get; set; }

        /// <summary>
        /// <p>Executed SQL statement.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecSql")]
        public string ExecSql{ get; set; }

        /// <summary>
        /// <p>Execution duration, in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTime")]
        public long? ExecTime{ get; set; }

        /// <summary>
        /// <p>Metric ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexId")]
        public string IndexId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataResult", this.DataResult);
            this.SetParamSimple(map, prefix + "ExecSql", this.ExecSql);
            this.SetParamSimple(map, prefix + "ExecTime", this.ExecTime);
            this.SetParamSimple(map, prefix + "IndexId", this.IndexId);
        }
    }
}

