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

namespace TencentCloud.Ciam.V20220331.Models
{
    using System.Collections.Generic;

    public class ListLogMessageByConditionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// User pool ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserStoreId")]
        public string UserStoreId{ get; set; }

        /// <summary>
        /// Pagination data
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pageable")]
        public Pageable Pageable{ get; set; }

        /// <summary>
        /// Start timestamp accurate to the millisecond
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// Valid values of `Key`: `events`.
        /// 
        /// <li> **events** </li>	Values can be one or multiple items in ["SIGNUP", "USER_UPDATE", "USER_DELETE", "USER_CREATE", "ACCOUNT_LINKING"].
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserStoreId", this.UserStoreId);
            this.SetParamObj(map, prefix + "Pageable.", this.Pageable);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
        }
    }
}

