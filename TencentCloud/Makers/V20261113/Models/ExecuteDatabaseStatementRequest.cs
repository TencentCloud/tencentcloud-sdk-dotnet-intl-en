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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class ExecuteDatabaseStatementRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ID of the platform-managed PostgreSQL database. The database must be in the READY state.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// <p>Only ADMIN is supported. The lowercase admin is compatible for backward compatibility.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// <p>SQL statement to execute, up to 10,000 characters. When executed through the console, each statement has a timeout of 15 seconds and returns up to 200 rows.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQL")]
        public string SQL{ get; set; }

        /// <summary>
        /// <p>Binding parameters, as a JSON array string. Only one SQL statement is allowed when this parameter is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Parameters")]
        public string Parameters{ get; set; }

        /// <summary>
        /// <p>Workspace ID. It must belong to the current account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "SQL", this.SQL);
            this.SetParamSimple(map, prefix + "Parameters", this.Parameters);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
        }
    }
}

