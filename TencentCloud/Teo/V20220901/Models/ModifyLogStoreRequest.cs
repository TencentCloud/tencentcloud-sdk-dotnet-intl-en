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

    public class ModifyLogStoreRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The ID of the site to which the log repository to be modified belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>The ID of the log repository to be modified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogStoreId")]
        public string LogStoreId{ get; set; }

        /// <summary>
        /// <p>The retention period of logs in the log repository, in the unit of days. Valid values: <ul><li>31; </li><li>183; </li><li>365. </li></ul><strong>Note</strong>: After the log retention period is modified, both existing logs and new logs will be evicted according to the modified retention period, which takes effect in about 24 hours. <strong>You cannot modify the retention period again before the previous modification takes effect. Modify it with caution.</strong></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetentionDays")]
        public long? RetentionDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "LogStoreId", this.LogStoreId);
            this.SetParamSimple(map, prefix + "RetentionDays", this.RetentionDays);
        }
    }
}

