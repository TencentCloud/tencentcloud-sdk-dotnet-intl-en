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

namespace TencentCloud.Teo.V20220901.Models
{
    using System.Collections.Generic;

    public class LogStore : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the zone to which the log store belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Log store ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreId")]
        public string LogStoreId{ get; set; }

        /// <summary>
        /// <p>Log type. Valid values:</p><ul><li>l7-access-logs: L7 access logs;</li><li>web-attack: Managed rule logs.</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogType")]
        public string LogType{ get; set; }

        /// <summary>
        /// <p>Data area. Valid values:</p><ul><li>mainland: Chinese mainland;</li><li>overseas: Global (excluding the Chinese mainland).</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// <p>Current storage capacity of the log store, in the unit of <code>Byte</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedStorageSize")]
        public long? UsedStorageSize{ get; set; }

        /// <summary>
        /// <p>Retention period of logs in the log store, in the unit of days. Valid values:</p><ul><li>31;</li><li>183;</li><li>365.</li></ul><p></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public long? RetentionDays{ get; set; }

        /// <summary>
        /// <p>List of log source details in the log store.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSources")]
        public LogStoreDataSource[] DataSources{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "LogStoreId", this.LogStoreId);
            this.SetParamSimple(map, prefix + "LogType", this.LogType);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "UsedStorageSize", this.UsedStorageSize);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
            this.SetParamArrayObj(map, prefix + "DataSources.", this.DataSources);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
        }
    }
}

