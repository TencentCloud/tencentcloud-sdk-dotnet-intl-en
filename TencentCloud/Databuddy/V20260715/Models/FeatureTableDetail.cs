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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class FeatureTableDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of primary key fields of the feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryKeys")]
        public string[] PrimaryKeys{ get; set; }

        /// <summary>
        /// Name of the timestamp field of the feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimestampField")]
        public string TimestampField{ get; set; }

        /// <summary>
        /// Name of the source table (offline table) corresponding to the online feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTableName")]
        public string SourceTableName{ get; set; }

        /// <summary>
        /// ID of the workflow associated with the online feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// Name of the online feature table generated from the offline feature table.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineTableName")]
        public string OnlineTableName{ get; set; }

        /// <summary>
        /// <p>Type of the online feature table generated from the offline feature table. Valid values: TENCENT_POSTGRESQL | REDIS. Default value: TENCENT_POSTGRESQL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineTableType")]
        public string OnlineTableType{ get; set; }

        /// <summary>
        /// <p>ConnectionId of the online feature table generated from the offline feature table.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "PrimaryKeys.", this.PrimaryKeys);
            this.SetParamSimple(map, prefix + "TimestampField", this.TimestampField);
            this.SetParamSimple(map, prefix + "SourceTableName", this.SourceTableName);
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamSimple(map, prefix + "OnlineTableName", this.OnlineTableName);
            this.SetParamSimple(map, prefix + "OnlineTableType", this.OnlineTableType);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
        }
    }
}

