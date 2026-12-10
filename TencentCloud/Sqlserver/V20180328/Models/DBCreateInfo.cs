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

namespace TencentCloud.Sqlserver.V20180328.Models
{
    using System.Collections.Generic;

    public class DBCreateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Database name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBName")]
        public string DBName{ get; set; }

        /// <summary>
        /// Character set, which can be queried by the `DescribeDBCharsets` API. Default value: `Chinese_PRC_CI_AS`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Charset")]
        public string Charset{ get; set; }

        /// <summary>
        /// Database account permission information
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Accounts")]
        public AccountPrivilege[] Accounts{ get; set; }

        /// <summary>
        /// Remarks
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DBName", this.DBName);
            this.SetParamSimple(map, prefix + "Charset", this.Charset);
            this.SetParamArrayObj(map, prefix + "Accounts.", this.Accounts);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

