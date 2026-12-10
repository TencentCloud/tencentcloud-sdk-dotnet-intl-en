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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class Database : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Database name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Specifies the database owner.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseOwner")]
        public string DatabaseOwner{ get; set; }

        /// <summary>
        /// Specifies the database character encoding.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encoding")]
        public string Encoding{ get; set; }

        /// <summary>
        /// Specifies the database sorting rule.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Collate")]
        public string Collate{ get; set; }

        /// <summary>
        /// Specifies the character category of the database.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ctype")]
        public string Ctype{ get; set; }

        /// <summary>
        /// Specifies whether the database allows connections.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowConn")]
        public bool? AllowConn{ get; set; }

        /// <summary>
        /// Maximum number of connections for the database. -1 indicates unlimited.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnLimit")]
        public long? ConnLimit{ get; set; }

        /// <summary>
        /// Specifies the database permission list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Privileges")]
        public string Privileges{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "DatabaseOwner", this.DatabaseOwner);
            this.SetParamSimple(map, prefix + "Encoding", this.Encoding);
            this.SetParamSimple(map, prefix + "Collate", this.Collate);
            this.SetParamSimple(map, prefix + "Ctype", this.Ctype);
            this.SetParamSimple(map, prefix + "AllowConn", this.AllowConn);
            this.SetParamSimple(map, prefix + "ConnLimit", this.ConnLimit);
            this.SetParamSimple(map, prefix + "Privileges", this.Privileges);
        }
    }
}

