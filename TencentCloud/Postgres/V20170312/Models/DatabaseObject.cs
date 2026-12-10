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

    public class DatabaseObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Specifies the supported object types in the database: account, database, schema, sequence, procedure, type, function, table, view, matview, column.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectType")]
        public string ObjectType{ get; set; }

        /// <summary>
        /// Specifies the database object name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ObjectName")]
        public string ObjectName{ get; set; }

        /// <summary>
        /// Describes the database object and the database name it belongs to. this parameter is required when the description object type is not database.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Specifies the schema name of the database object to describe. this parameter is required when the description object is not database or schema.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemaName")]
        public string SchemaName{ get; set; }

        /// <summary>
        /// Specifies the database object to describe and the table name it belongs to. this parameter is required when the object type is column.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ObjectType", this.ObjectType);
            this.SetParamSimple(map, prefix + "ObjectName", this.ObjectName);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "SchemaName", this.SchemaName);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
        }
    }
}

