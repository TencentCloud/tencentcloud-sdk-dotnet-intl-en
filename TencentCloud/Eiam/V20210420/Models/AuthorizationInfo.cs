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

namespace TencentCloud.Eiam.V20210420.Models
{
    using System.Collections.Generic;

    public class AuthorizationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique application ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// Application name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// Type name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityName")]
        public string EntityName{ get; set; }

        /// <summary>
        /// Unique type ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public string EntityId{ get; set; }

        /// <summary>
        /// Last update time in ISO 8601 format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastModifiedDate")]
        public string LastModifiedDate{ get; set; }

        /// <summary>
        /// Unique authorization type ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationId")]
        public string AuthorizationId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "EntityName", this.EntityName);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
            this.SetParamSimple(map, prefix + "LastModifiedDate", this.LastModifiedDate);
            this.SetParamSimple(map, prefix + "AuthorizationId", this.AuthorizationId);
        }
    }
}

