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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ExposeTrendItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of fully exposed services.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenCount")]
        public ulong? OpenCount{ get; set; }

        /// <summary>
        /// Number of services with restricted access.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclCount")]
        public ulong? AclCount{ get; set; }

        /// <summary>
        /// Number of inaccessible services.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloseCount")]
        public ulong? CloseCount{ get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OpenCount", this.OpenCount);
            this.SetParamSimple(map, prefix + "AclCount", this.AclCount);
            this.SetParamSimple(map, prefix + "CloseCount", this.CloseCount);
            this.SetParamSimple(map, prefix + "Date", this.Date);
        }
    }
}

